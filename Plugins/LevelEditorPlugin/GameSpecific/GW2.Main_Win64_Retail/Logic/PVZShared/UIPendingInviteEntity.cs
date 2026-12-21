using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIPendingInviteEntityData")]
	public class UIPendingInviteEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPendingInvite";

		public UIPendingInviteEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

