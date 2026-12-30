extends SpineSprite

@onready var cheek := %Cheek
@onready var center := $Center
@onready var head = %Head

class YoungchunProperties:
	var dragging: bool = false
	var tween: Tween
	var cheek_pull_fixed_point: Vector2 = Vector2.ZERO
	var node: SpineSprite
	var cheek: SpineBoneNode
	
	var animation_state: SpineAnimationState
	
	func setting_up(node_1: SpineSprite, cheek_1: SpineBoneNode):
		node = node_1
		cheek = cheek_1
		animation_state = node.get_animation_state()
		
	func start_pull():
		if node.get_local_mouse_position().distance_to(cheek.position) > 60.0:
			return
		
		if tween and  tween.is_valid():
			tween.kill()
		
		dragging = true
		cheek.bone_mode = SpineConstant.BoneMode_Drive
		node.get_animation_state().set_animation("Touch_Idle")
			
		
	func set_cheek_fixed_point():
		var skel := node.get_skeleton()
		var entry_touch_end := animation_state.set_animation("Touch_End")
		entry_touch_end.set_track_time(0)
		entry_touch_end.set_time_scale(0)
		node.update_skeleton(0)
		var bone := skel.find_bone("Character_Ball_Move")
		cheek_pull_fixed_point= node.to_local(bone.get_global_transform().origin)
		skel.set_bones_to_setup_pose()
		
			
	func end_pull():
		dragging = false
		
		tween = node.create_tween().set_trans(Tween.TRANS_ELASTIC).set_ease(Tween.EASE_OUT)
		tween.tween_property(cheek, "position", cheek_pull_fixed_point,0.3).from(cheek.position)
	
		var entry_touch_end := animation_state.set_animation("Touch_End",false,0)
		animation_state.add_animation("Idle_1", 0, true, 0)
		
		entry_touch_end.set_track_time(0)
		entry_touch_end.set_time_scale(0)
		
		tween.finished.connect(func(): 
			entry_touch_end.set_time_scale(1)
			cheek.bone_mode = SpineConstant.BoneMode_Follow
		)

var yc := YoungchunProperties.new()

func _ready() -> void:
	yc.setting_up(self,cheek)
	yc.set_cheek_fixed_point()
	
	get_animation_state().set_animation("Idle_1")

func _input(event: InputEvent) -> void:
	if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		if event.pressed:
			yc.start_pull()
		elif yc.dragging:
			yc.end_pull()
			
func _process(_delta: float):
	if yc.dragging:
		var pos := get_local_mouse_position()
		cheek.position = Vector2(clampf(pos.x, -140, -80), clampf(pos.y, -160, -90))
