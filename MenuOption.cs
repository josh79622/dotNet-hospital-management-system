using System;

public class MenuOption
{
	public string Name { get; set; }
	public Action Callback {  get; set; }
	public bool isHovered { get; set; }
}
