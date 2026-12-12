shader_type canvas_item;
render_mode blend_mix;

uniform vec4 outline_color : source_color = vec4(0.98, 0.77, 0.40, 1.0);
uniform float width_px : hint_range(0.0, 2.0) = 1.0;

void fragment() {
    vec4 pixel = texture(TEXTURE, UV);
    vec2 step_uv = TEXTURE_PIXEL_SIZE * width_px;
    float neighbor = texture(TEXTURE, UV + vec2(step_uv.x, 0.0)).a;
    neighbor = max(neighbor, texture(TEXTURE, UV - vec2(step_uv.x, 0.0)).a);
    neighbor = max(neighbor, texture(TEXTURE, UV + vec2(0.0, step_uv.y)).a);
    neighbor = max(neighbor, texture(TEXTURE, UV - vec2(0.0, step_uv.y)).a);
    COLOR = pixel.a > 0.01 ? pixel : vec4(outline_color.rgb, neighbor * outline_color.a);
}
