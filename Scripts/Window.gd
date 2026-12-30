extends Node2D
@onready var yc = $YoungChun;
@onready var st = $StatusBar;

func _ready():
	var width = yc.get_skeleton().get_data().get_width();
	var height = yc.get_skeleton().get_data().get_height();

	get_window().size = Vector2i(width,height);

	st.ItemSelected.connect(_test1)

func _test1(idx: int):
	print(idx)
