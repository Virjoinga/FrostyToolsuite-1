using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "FaceposerEntityData")]
	public class FaceposerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Faceposer";

		public FaceposerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

