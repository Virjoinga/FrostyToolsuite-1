using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CompareLocalPlayerIdEntityData")]
	public class CompareLocalPlayerIdEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CompareLocalPlayerId";
		public override dynamic Realm => Data.Realm;

		public CompareLocalPlayerIdEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

