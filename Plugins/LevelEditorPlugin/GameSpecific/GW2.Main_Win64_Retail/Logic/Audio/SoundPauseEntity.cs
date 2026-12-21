using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundPauseEntityData")]
	public class SoundPauseEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundPause";

		public SoundPauseEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

