using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ModelAnimationEntityData")]
	public class ModelAnimationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModelAnimation";
		public override dynamic Realm => Data.Realm;

		public ModelAnimationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

