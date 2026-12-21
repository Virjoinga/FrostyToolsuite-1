using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "InputRestrictionEntityData")]
	public class InputRestrictionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "InputRestriction";

		public InputRestrictionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

