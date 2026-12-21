using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BFUIElementColorizedTextFieldEntityData")]
	public class BFUIElementColorizedTextFieldEntity : UIElementTextFieldEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BFUIElementColorizedTextField";

		public BFUIElementColorizedTextFieldEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

