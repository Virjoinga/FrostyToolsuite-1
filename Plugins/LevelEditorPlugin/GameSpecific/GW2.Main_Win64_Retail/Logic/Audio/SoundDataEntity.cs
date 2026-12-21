using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundDataEntityData")]
	public class SoundDataEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundData";

		public SoundDataEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

