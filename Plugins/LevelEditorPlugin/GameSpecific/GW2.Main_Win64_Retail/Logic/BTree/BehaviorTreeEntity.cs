using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BehaviorTreeEntityData")]
	public class BehaviorTreeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BehaviorTree";
		public override dynamic Realm => Data.Realm;

		public BehaviorTreeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

