using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlayAnimationEntityData")]
	public class PlayAnimationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayAnimation";
		public override dynamic Realm => Data.Realm;

		public PlayAnimationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

