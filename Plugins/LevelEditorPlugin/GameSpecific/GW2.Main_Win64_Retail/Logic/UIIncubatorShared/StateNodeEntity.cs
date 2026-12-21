using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StateNodeEntityData")]
	public class StateNodeEntity : StateNodeEntityBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "StateNode";
		public override dynamic Realm => Data.Realm;

		public StateNodeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

