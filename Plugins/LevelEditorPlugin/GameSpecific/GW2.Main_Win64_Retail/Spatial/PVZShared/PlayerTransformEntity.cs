using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlayerTransformEntityData")]
	public class PlayerTransformEntity : GameComponentEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public PlayerTransformEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

