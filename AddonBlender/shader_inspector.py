bl_info = {
    "name": "Shader Inspector 5.1",
    "author": "Danny Watser",
    "version": (0, 1, 0),
    "blender": (5, 1, 0),
    "location": "Shader Editor > N-panel > Shader Inspector",
    "description": "Обход и вывод информации по нодам шейдерного дерева",
    "category": "Node",
}

import bpy
import json
import os
from mathutils import Vector, Color
from bpy.types import bpy_prop_array, bpy_prop_collection
from bpy_extras.io_utils import ExportHelper
from bpy.props import StringProperty

import os
import bpy

def _image_abs_path(image):
    if not image:
        return None
    raw = bpy.path.abspath(image.filepath, library=image.library)
    return os.path.normpath(raw)


def _simple_value(v):
    if isinstance(v, (Vector, Color, bpy_prop_array)):
        return [float(x) for x in v]

    if isinstance(v, (list, tuple)):
        return [_simple_value(x) for x in v]

    if isinstance(v, (str, int, float, bool)) or v is None:
        return v

    return str(v)

def srgb_to_linear_channel(c):
    if c <= 0.04045:
        return c / 12.92
    return ((c + 0.055) / 1.055) ** 2.4


def srgb_to_linear_rgb(rgb):
    return [srgb_to_linear_channel(float(c)) for c in rgb]

IGNORED_PROP_PREFIXES = ("bl_",)
IGNORED_PROP_EXACT = {
    "rna_type",
    "internal_links",
}

def _is_useful_prop_name(name: str) -> bool:
    if any(name.startswith(p) for p in IGNORED_PROP_PREFIXES):
        return False
    if name in IGNORED_PROP_EXACT:
        return False
    return True

def _node_uid(node, tree_path):
    path_str = "/".join(tree_path) if tree_path else ""
    mat_name = node.id_data.name_full
    return f"{mat_name}|{path_str}|{node.bl_idname}|{node.name}"

def traverse_shader_tree(mat, report_fn=print):
    if not mat:
        report_fn("Материал не найден!")
        return

    if not mat.use_nodes:
        report_fn("У материала отключены ноды (use_nodes = False)")
        return

    tree = mat.node_tree
    if not tree:
        report_fn("Дерево нод не найдено!")
        return

    def print_node(node, indent=0, tree_path=None):
        if tree_path is None:
            tree_path = []
        prefix = "  " * indent

        report_fn(f"\n{prefix}{'=' * 60}")
        report_fn(f"{prefix}НОДА: {node.name if node.name else '(без имени)'}")
        report_fn(f"{prefix}Тип: {node.type} ({node.bl_idname})")
        report_fn(f"{prefix}UID: {_node_uid(node, tree_path)}")
        report_fn(f"{prefix}Python ID: {id(node)}")
        report_fn(f"{prefix}Позиция: x={node.location[0]:.1f}, y={node.location[1]:.1f}")
        report_fn(f"{prefix}Размер: x={node.width:.1f}, y={node.height:.1f}")
        report_fn(
            f"{prefix}Пользовательские данные: {node.label if node.label else '(нет)'}, "
            f"{node.color if hasattr(node, 'color') else '(нет)'}"
        )

        report_fn(
            f"{prefix}Статус: {'Включена' if not node.mute else 'Заглушена (mute)'}, "
            f"{'Выбрана' if node.select else 'Не выбрана'}"
        )

        report_fn(f"{prefix}\nInputs ({len(node.inputs)}):")
        for socket in node.inputs:
            dv = getattr(socket, "default_value", None)
            dv_simple = _simple_value(dv)

            links_info = []
            if socket.is_linked:
                for link in socket.links:
                    src_node = link.from_node
                    links_info.append(
                        f"{src_node.name} (UID={_node_uid(src_node, tree_path)})"
                    )
            links_str = ", ".join(links_info) if links_info else "—"

            report_fn(
                f"{prefix}  • {socket.name if socket.name else '(без имени)'} "
                f"(type={socket.type}, linked={socket.is_linked}, default={dv_simple})"
            )
            report_fn(f"{prefix}    ← из нод: {links_str}")

        report_fn(f"{prefix}\nOutputs ({len(node.outputs)}):")
        for socket in node.outputs:
            dv = getattr(socket, "default_value", None)
            dv_simple = _simple_value(dv)

            links_info = []
            if socket.is_linked:
                for link in socket.links:
                    dst_node = link.to_node
                    links_info.append(
                        f"{dst_node.name} (UID={_node_uid(dst_node, tree_path)})"
                    )
            links_str = ", ".join(links_info) if links_info else "—"

            report_fn(
                f"{prefix}  • {socket.name if socket.name else '(без имени)'} "
                f"(type={socket.type}, linked={socket.is_linked}, default={dv_simple})"
            )
            report_fn(f"{prefix}    → в ноды: {links_str}")

        report_fn(f"{prefix}\nСвойства ноды:")
        props = {}
        for prop_name in dir(node):
            if prop_name.startswith("_"):
                continue
            if prop_name in [
                "name", "label", "color", "location", "width", "height",
                "inputs", "outputs", "select", "mute", "type", "bl_idname",
                "node_tree", "rna_type", "parent", "internal_links", "image",
            ]:
                continue
            if not _is_useful_prop_name(prop_name):
                continue
            try:
                val = getattr(node, prop_name)
            except Exception:
                continue

            if callable(val) or isinstance(val, (bpy_prop_array, bpy_prop_collection)):
                continue

            sval = _simple_value(val)
            if isinstance(sval, str) and (sval.startswith("<bpy_struct") or len(sval) > 200):
                continue

            props[prop_name] = sval

        if props:
            for prop_name, prop_value in props.items():
                report_fn(f"{prefix}  {prop_name} = {prop_value}")
        else:
            report_fn(f"{prefix}  (нет доступных свойств)")

        if node.type == 'GROUP' and getattr(node, "node_tree", None):
            report_fn(f"{prefix}\n[РЕКУРСИЯ: Входим в группу нод '{node.node_tree.name}']")
            traverse_node_tree_recursive(node.node_tree, indent + 1, tree_path + [node.name])

    def traverse_node_tree_recursive(tree, indent=0, tree_path=None):
        if tree_path is None:
            tree_path = []
        report_fn(f"\n{'  ' * indent}{'#' * 60}")
        report_fn(f"{'  ' * indent}ДЕРЕВО НОД: {tree.name}")
        report_fn(f"{'  ' * indent}{'#' * 60}")

        for node in tree.nodes:
            print_node(node, indent, tree_path)

    report_fn(f"\n{'#' * 70}")
    report_fn(f"# МАТЕРИАЛ: {mat.name}")
    report_fn(f"# Активный рендер: {bpy.context.scene.render.engine}")
    report_fn(f"# Всего нод в корне: {len(tree.nodes)}")
    report_fn(f"{'#' * 70}")

    traverse_node_tree_recursive(tree, 0, [])

    report_fn(f"\n{'=' * 70}")
    report_fn("СВОДКА:")
    report_fn(f"  Всего нод: {len(tree.nodes)}")

    node_types = {}
    for node in tree.nodes:
        node_types[node.bl_idname] = node_types.get(node.bl_idname, 0) + 1

    report_fn("  Распределение по типам:")
    for bl_idname, count in sorted(node_types.items(), key=lambda x: -x[1]):
        report_fn(f"    • {bl_idname}: {count}")

    report_fn(f"  Всего связей (links): {len(tree.links)}")

    group_nodes = [n for n in tree.nodes if n.type == 'GROUP']
    if group_nodes:
        report_fn(f"  Групп нод: {len(group_nodes)}")
        for gn in group_nodes:
            group_name = gn.node_tree.name if gn.node_tree else '(нет)'
            report_fn(f"    • {gn.name} → {group_name}")

    report_fn(f"{'=' * 70}\n")

def collect_nodes_from_tree(mat):
    nodes_data = []
    node_id_map = {}

    if not mat or not mat.use_nodes or not mat.node_tree:
        return nodes_data, node_id_map

    visited_trees = set()
    next_id = 1

    def collect_from_node_tree(node_tree, tree_path):
        nonlocal next_id
        if node_tree in visited_trees:
            return
        visited_trees.add(node_tree)

        for node in node_tree.nodes:
            if node not in node_id_map:
                node_id_map[node] = next_id
                next_id += 1

            node_id = node_id_map[node]

            color_raw = _simple_value(node.color) if hasattr(node, "color") else None
            color_linear = (
                srgb_to_linear_rgb(color_raw)
                if isinstance(color_raw, list) and len(color_raw) >= 3
                else None
            )

            image_info = None
            if node.bl_idname == "ShaderNodeTexImage" and getattr(node, "image", None):
                img = node.image
                image_info = {
                    "name": img.name,
                    "filepath": img.filepath,
                    "filepath_abs": _image_abs_path(img),
                }

            node_dict = {
                "id": node_id,
                "name": node.name,
                "type": node.type,
                "bl_idname": node.bl_idname,
                "label": node.label,
                "color": color_raw,
                "color_linear": color_linear,
                "location": _simple_value(node.location),
                "width": node.width,
                "height": node.height,
                "mute": node.mute,
                "select": node.select,
                "tree_path": list(tree_path),
                "inputs": [],
                "outputs": [],
                "properties": {},
                "image": image_info,
            }

            for sock in node.inputs:
                dv = getattr(sock, "default_value", None)
                dv_simple = _simple_value(dv)

                dv_linear = None
                if sock.type == 'RGBA' and isinstance(dv_simple, list) and len(dv_simple) >= 3:
                    rgb = dv_simple[:3]
                    alpha = dv_simple[3] if len(dv_simple) > 3 else 1.0
                    dv_linear = srgb_to_linear_rgb(rgb) + [alpha]

                node_dict["inputs"].append({
                    "name": sock.name,
                    "type": sock.type,
                    "is_linked": sock.is_linked,
                    "hide_value": getattr(sock, "hide_value", False),
                    "default_value": dv_simple,
                    "default_value_linear": dv_linear,
                })

            for sock in node.outputs:
                dv = getattr(sock, "default_value", None)
                dv_simple = _simple_value(dv)
                node_dict["outputs"].append({
                    "name": sock.name,
                    "type": sock.type,
                    "is_linked": sock.is_linked,
                    "hide_value": getattr(sock, "hide_value", False),
                    "default_value": dv_simple,
                })

            props = {}
            for prop_name in dir(node):
                if prop_name.startswith("_"):
                    continue
                if prop_name in [
                    "name", "label", "color", "location", "width", "height",
                    "inputs", "outputs", "select", "mute", "type", "bl_idname",
                    "node_tree", "parent", "image",
                ]:
                    continue
                if not _is_useful_prop_name(prop_name):
                    continue

                try:
                    val = getattr(node, prop_name)
                except Exception:
                    continue

                if callable(val) or isinstance(val, (bpy_prop_array, bpy_prop_collection)):
                    continue

                sval = _simple_value(val)
                if isinstance(sval, str) and (sval.startswith("<bpy_struct") or len(sval) > 200):
                    continue

                props[prop_name] = sval

            node_dict["properties"] = props
            nodes_data.append(node_dict)

            if node.type == 'GROUP' and getattr(node, "node_tree", None):
                collect_from_node_tree(
                    node.node_tree,
                    tree_path + [node.name],
                )

    collect_from_node_tree(mat.node_tree, tree_path=[])
    return nodes_data, node_id_map

def collect_links_from_tree(mat, node_id_map):
    links_data = []
    if not mat or not mat.use_nodes or not mat.node_tree:
        return links_data

    visited_trees = set()

    def collect_from_node_tree(node_tree, tree_path):
        if node_tree in visited_trees:
            return
        visited_trees.add(node_tree)

        for link in node_tree.links:
            from_node = link.from_node
            to_node = link.to_node
            from_socket = link.from_socket
            to_socket = link.to_socket

            from_id = node_id_map.get(from_node)
            to_id = node_id_map.get(to_node)

            if from_id is None or to_id is None:
                continue

            links_data.append({
                "from_id": from_id,
                "from_output_name": from_socket.name,
                "to_id": to_id,
                "to_input_name": to_socket.name,
            })

        for node in node_tree.nodes:
            if node.type == 'GROUP' and getattr(node, "node_tree", None):
                collect_from_node_tree(node.node_tree, tree_path + [node.name])

    collect_from_node_tree(mat.node_tree, tree_path=[])
    return links_data

def export_material_nodes_to_json(mat, filepath=None):
    if not mat:
        raise ValueError("Материал не задан")

    nodes, node_id_map = collect_nodes_from_tree(mat)
    links = collect_links_from_tree(mat, node_id_map)

    material_info = {
        "name": mat.name,
        "use_nodes": mat.use_nodes,
        "blend_method": getattr(mat, "blend_method", None),
        "shadow_method": getattr(mat, "shadow_method", None),
        "use_backface_culling": getattr(mat, "use_backface_culling", None),
        "use_screen_refraction": getattr(mat, "use_screen_refraction", None),
        "pass_index": mat.pass_index,
    }

    data = {
        "material": material_info,
        "nodes": nodes,
        "links": links,
    }

    if filepath is None:
        base = bpy.path.basename(bpy.data.filepath)
        if not base:
            base = "untitled.blend"
        name = os.path.splitext(base)[0]
        dirpath = bpy.path.abspath("//")
        filepath = os.path.join(dirpath, f"{name}_{mat.name}_nodes.json")

    with open(filepath, "w", encoding="utf-8") as f:
        json.dump(data, f, ensure_ascii=False, indent=2)

    return filepath

class NODE_OT_export_shader_json(bpy.types.Operator, ExportHelper):
    bl_idname = "node.export_shader_json"
    bl_label = "Export Shader JSON"

    filename_ext = ".json"
    filter_glob: StringProperty(
        default="*.json",
        options={'HIDDEN'},
    )

    def execute(self, context):
        obj = context.active_object
        if not obj:
            self.report({'WARNING'}, "Нет активного объекта")
            return {'CANCELLED'}

        mat = getattr(obj, "active_material", None)
        if not mat:
            self.report({'WARNING'}, "У объекта нет активного материала")
            return {'CANCELLED'}

        filepath = self.filepath
        try:
            export_material_nodes_to_json(mat, filepath=filepath)
        except Exception as e:
            self.report({'ERROR'}, f"Ошибка экспорта: {e}")
            return {'CANCELLED'}

        self.report({'INFO'}, f"JSON экспортирован: {filepath}")
        return {'FINISHED'}

class NODE_OT_shader_inspect(bpy.types.Operator):
    bl_idname = "node.shader_inspect"
    bl_label = "Проанализировать шейдер"
    bl_options = {'REGISTER'}

    def execute(self, context):
        obj = context.active_object
        if not obj:
            self.report({'WARNING'}, "Нет активного объекта")
            return {'CANCELLED'}

        mat = getattr(obj, "active_material", None)
        if not mat:
            self.report({'WARNING'}, "У объекта нет активного материала")
            return {'CANCELLED'}

        traverse_shader_tree(mat, report_fn=print)

        filepath = export_material_nodes_to_json(mat)
        print(f"\nJSON export: {filepath}\n")

        self.report({'INFO'}, f"JSON шейдера '{mat.name}' сохранён: {os.path.basename(filepath)}")
        return {'FINISHED'}


class NODE_PT_shader_inspector(bpy.types.Panel):
    bl_label = "Shader Inspector"
    bl_space_type = 'NODE_EDITOR'
    bl_region_type = 'UI'
    bl_category = "Shader Inspector"

    @classmethod
    def poll(cls, context):
        return context.space_data and context.space_data.tree_type == 'ShaderNodeTree'

    def draw(self, context):
        layout = self.layout
        col = layout.column(align=True)
        col.label(text="Анализ активного материала:")
        col.operator("node.shader_inspect", icon='INFO')

        col.separator()
        col.label(text="Экспорт JSON:")
        col.operator("node.export_shader_json", icon='FILE_TICK')


classes = (
    NODE_OT_shader_inspect,
    NODE_OT_export_shader_json,
    NODE_PT_shader_inspector,
)


def register():
    for cls in classes:
        bpy.utils.register_class(cls)


def unregister():
    for cls in reversed(classes):
        bpy.utils.unregister_class(cls)


if __name__ == "__main__":
    register()