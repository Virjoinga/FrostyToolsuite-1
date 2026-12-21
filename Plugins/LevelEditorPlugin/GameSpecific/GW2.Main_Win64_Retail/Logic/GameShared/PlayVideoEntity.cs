using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlayVideoEntityData")]
	public class PlayVideoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayVideo";

		public PlayVideoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

