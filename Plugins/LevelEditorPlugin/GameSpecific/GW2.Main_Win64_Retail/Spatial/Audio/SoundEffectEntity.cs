using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundEffectEntityData")]
	public class SoundEffectEntity : ChildEffectEntity
	{
		public new dynamic Data => data;

		public SoundEffectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

