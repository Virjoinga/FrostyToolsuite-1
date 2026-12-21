using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EmitterEntityData")]
	public class EmitterEntity : ChildEffectEntity
	{
		public new dynamic Data => data;

		public EmitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

