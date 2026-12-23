shader_type canvas_item;

uniform float alpha_threshold : hint_range(0.0,1.0) = 0.1;
uniform bool enable_line = false;
void fragment() {
	vec4 curr_color = texture(TEXTURE,UV);
	
	if (enable_line && curr_color.a > 0.0) {
		vec2 ps = TEXTURE_PIXEL_SIZE;
		float a1 = textureLod(TEXTURE, UV + vec2(-ps.x, -ps.y), 0.0).a; // Chéo trên trái
        float a2 = textureLod(TEXTURE, UV + vec2(0.0, -ps.y), 0.0).a;   // Trên
        float a3 = textureLod(TEXTURE, UV + vec2(ps.x, -ps.y), 0.0).a;  // Chéo trên phải
        float a4 = textureLod(TEXTURE, UV + vec2(-ps.x, 0.0), 0.0).a;   // Trái
        float a5 = textureLod(TEXTURE, UV + vec2(ps.x, 0.0), 0.0).a;    // Phải
        float a6 = textureLod(TEXTURE, UV + vec2(-ps.x, ps.y), 0.0).a;  // Chéo dưới trái
        float a7 = textureLod(TEXTURE, UV + vec2(0.0, ps.y), 0.0).a;    // Dưới
        float a8 = textureLod(TEXTURE, UV + vec2(ps.x, ps.y), 0.0).a;   // Chéo dưới phải
		float min_neighbor_alpha = min(min(min(a1, a2), min(a3, a4)), min(min(a5, a6), min(a7, a8)));
		if (min_neighbor_alpha < alpha_threshold) {
            curr_color.a = 0.0;
        }
	}
	COLOR = curr_color;
}
