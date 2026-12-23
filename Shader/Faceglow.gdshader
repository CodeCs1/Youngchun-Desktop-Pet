shader_type canvas_item;

uniform vec4 color : source_color;

void fragment() {
	vec4 curr_color = texture(TEXTURE, UV);
	COLOR = vec4(color.rgb, curr_color.a/0.55);
}