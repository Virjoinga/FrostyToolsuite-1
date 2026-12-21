using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundAssetSwitcherEntityData")]
	public class SoundAssetSwitcherEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundAssetSwitcher";

		public SoundAssetSwitcherEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

