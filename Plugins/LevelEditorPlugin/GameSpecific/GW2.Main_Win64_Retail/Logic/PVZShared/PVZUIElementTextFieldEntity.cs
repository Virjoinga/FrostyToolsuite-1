using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIElementTextFieldEntityData")]
	public class PVZUIElementTextFieldEntity : UIElementTextFieldEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIElementTextField";

		public PVZUIElementTextFieldEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

