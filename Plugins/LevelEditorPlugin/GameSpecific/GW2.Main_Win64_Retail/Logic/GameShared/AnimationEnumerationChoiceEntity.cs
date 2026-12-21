using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AnimationEnumerationChoiceEntityData")]
	public class AnimationEnumerationChoiceEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AnimationEnumerationChoice";
		public override dynamic Realm => Data.Realm;

		public AnimationEnumerationChoiceEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

