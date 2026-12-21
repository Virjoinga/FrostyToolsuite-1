using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GrammarStateEntityData")]
	public class GrammarStateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "GrammarState";
		public override dynamic Realm => Data.Realm;

		public GrammarStateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

