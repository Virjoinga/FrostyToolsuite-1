using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "LocalPlayerGateEntityData")]
	public class LocalPlayerGateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LocalPlayerGate";
		public override dynamic Realm => Data.Realm;

		public LocalPlayerGateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

