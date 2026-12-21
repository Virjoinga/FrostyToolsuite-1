using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "EmitterEntityData")]
	public class EmitterEntity : EffectEntity
	{
		public new dynamic Data => data;

		public EmitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

