using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "TransformSpaceEntityData")]
	public class TransformSpaceEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransformSpace";
		public override dynamic Realm => Data.Realm;

		public TransformSpaceEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
