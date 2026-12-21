using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TransformSnapToGroundEntityData")]
	public class TransformSnapToGroundEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransformSnapToGround";
		public override dynamic Realm => Data.Realm;

		public TransformSnapToGroundEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

