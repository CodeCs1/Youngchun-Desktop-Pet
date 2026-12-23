extends Camera2D

@export var spine_sprite: SpineSprite
@export var margin: float = 1.25

# Called when the node enters the scene tree for the first time.
func _ready():
	make_current()
	if spine_sprite:
		await get_tree().process_frame
		fit_2_spine()
		
func fit_2_spine():
	if not spine_sprite:
		return
	var skel = spine_sprite.get_skeleton()
	
	if not skel:
		return
		
	var spine_width = skel.get_data().get_width()
	var spine_height = skel.get_data().get_height()
	
	var sprite_size = Vector2(spine_width, spine_height) * spine_sprite.scale
	var viewport_size = get_viewport_rect().size
	var zoom_x = viewport_size.x / (sprite_size.x * margin)
	var zoom_y = viewport_size.y / (sprite_size.y * margin)
	var final_zoom = min(zoom_x, zoom_y)
	self.zoom = Vector2(final_zoom, final_zoom)
