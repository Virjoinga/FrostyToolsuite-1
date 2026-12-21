using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "CallFunctionEntityData")]
	public class CallFunctionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CallFunction";
		public override dynamic Realm => Data.Realm;

		public CallFunctionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
