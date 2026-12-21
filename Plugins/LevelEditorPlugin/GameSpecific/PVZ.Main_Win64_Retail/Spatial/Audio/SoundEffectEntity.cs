using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoundEffectEntityData")]
	public class SoundEffectEntity : EffectEntity
	{
		public new dynamic Data => data;

		public SoundEffectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

