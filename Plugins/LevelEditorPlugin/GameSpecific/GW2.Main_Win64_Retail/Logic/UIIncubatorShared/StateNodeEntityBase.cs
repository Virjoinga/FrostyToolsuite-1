using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StateNodeEntityBaseData")]
	public class StateNodeEntityBase : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StateNodeEntityBase";
		public override dynamic Realm => Data.Realm;

		public StateNodeEntityBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

