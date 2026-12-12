shader_type canvas_item;
render_mode blend_mix;

uniform float strength : hint_range(0.0, 0.3) = 0.11;

void fragment() {
    float scan = step(0.5, fract(UV.y * 180.0 * 0.5));
    float vignette = smoothstep(0.20, 0.72, distance(UV, vec2(0.5)));
    COLOR = vec4(0.02, 0.04, 0.07, strength * (scan * 0.55 + vignette * 0.65));
}
