using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILetterboxEntityData")]
	public class UILetterboxEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILetterbox";

		public UILetterboxEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

