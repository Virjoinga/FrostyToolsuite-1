using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZAttachAnimatablesEntityData")]
	public class PVZAttachAnimatablesEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZAttachAnimatables";

		public PVZAttachAnimatablesEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

