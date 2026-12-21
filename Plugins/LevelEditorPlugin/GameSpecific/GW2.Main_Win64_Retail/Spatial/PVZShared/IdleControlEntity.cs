using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "IdleControlEntityData")]
	public class IdleControlEntity : GameComponentEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public IdleControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

