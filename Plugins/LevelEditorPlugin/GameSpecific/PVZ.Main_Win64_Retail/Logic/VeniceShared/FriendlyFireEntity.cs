using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FriendlyFireEntityData")]
	public class FriendlyFireEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FriendlyFire";

		public FriendlyFireEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

