using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIMinimapVolumeEntityData")]
	public class UIMinimapVolumeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMinimapVolume";

		public UIMinimapVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

