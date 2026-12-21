using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LightEffectEntityData")]
	public class LightEffectEntity : ChildEffectEntity
	{
		public new dynamic Data => data;

		public LightEffectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

