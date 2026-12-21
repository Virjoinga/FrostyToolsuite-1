using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GpuEmitterEntityData")]
	public class GpuEmitterEntity : ChildEffectEntity
	{
		public new dynamic Data => data;

		public GpuEmitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

