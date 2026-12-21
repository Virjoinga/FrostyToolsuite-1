using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VisualEnvironmentEffectEntityData")]
	public class VisualEnvironmentEffectEntity : ChildEffectEntity
	{
		public new dynamic Data => data;

		public VisualEnvironmentEffectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

