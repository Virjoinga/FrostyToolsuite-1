using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WarpAnimationEntityData")]
	public class WarpAnimationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WarpAnimation";
		public override dynamic Realm => Data.Realm;

		public WarpAnimationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

