using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VisualEnvironmentEffectEntityData")]
	public class VisualEnvironmentEffectEntity : EffectEntity
	{
		public new dynamic Data => data;

		public VisualEnvironmentEffectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

