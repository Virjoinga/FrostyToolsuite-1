using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ClientEffectMaskVolumeEntityData")]
	public class ClientEffectMaskVolumeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientEffectMaskVolume";

		public ClientEffectMaskVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

