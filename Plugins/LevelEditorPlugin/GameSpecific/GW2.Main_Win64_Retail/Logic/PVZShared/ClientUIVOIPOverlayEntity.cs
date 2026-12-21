using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientUIVOIPOverlayEntityData")]
	public class ClientUIVOIPOverlayEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientUIVOIPOverlay";

		public ClientUIVOIPOverlayEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

