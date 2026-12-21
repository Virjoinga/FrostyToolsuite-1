using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ScoringEventListenerEntityData")]
	public class ScoringEventListenerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ScoringEventListener";
		public override dynamic Realm => Data.Realm;

		public ScoringEventListenerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

