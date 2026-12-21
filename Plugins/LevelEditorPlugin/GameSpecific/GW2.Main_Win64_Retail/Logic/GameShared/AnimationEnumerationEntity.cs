using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AnimationEnumerationEntityData")]
	public class AnimationEnumerationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AnimationEnumeration";
		public override dynamic Realm => Data.Realm;

		public AnimationEnumerationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

