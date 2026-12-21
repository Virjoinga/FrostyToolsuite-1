using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UICinematicSubtitleEntityData")]
	public class UICinematicSubtitleEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICinematicSubtitle";

		public UICinematicSubtitleEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

