extends Node2D
@onready var yc = $YoungChun;

func _ready():
	var width = yc.get_skeleton().get_data().get_width();
	var height = yc.get_skeleton().get_data().get_height();
	
	get_window().size = Vector2i(width,height);

	
