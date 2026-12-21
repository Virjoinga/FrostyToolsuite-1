using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "InputModifierEntityData")]
	public class InputModifierEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "InputModifier";

		public InputModifierEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

