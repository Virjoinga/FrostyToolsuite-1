using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DestroyEntityEntityData")]
	public class DestroyEntityEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DestroyEntity";
		public override dynamic Realm => Data.Realm;

		public DestroyEntityEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

