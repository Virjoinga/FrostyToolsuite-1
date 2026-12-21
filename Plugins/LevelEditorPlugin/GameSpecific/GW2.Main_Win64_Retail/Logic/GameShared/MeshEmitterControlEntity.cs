using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MeshEmitterControlEntityData")]
	public class MeshEmitterControlEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "MeshEmitterControl";

		public MeshEmitterControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

