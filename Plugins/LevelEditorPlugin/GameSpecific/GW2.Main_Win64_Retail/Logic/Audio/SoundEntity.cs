using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundEntityData")]
	public class SoundEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Sound";

		public SoundEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

