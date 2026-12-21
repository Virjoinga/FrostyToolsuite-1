using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VisualEnvironmentEntityData")]
	public class VisualEnvironmentEntity : GameComponentEntity
	{
		public new dynamic Data => data;

		public VisualEnvironmentEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

