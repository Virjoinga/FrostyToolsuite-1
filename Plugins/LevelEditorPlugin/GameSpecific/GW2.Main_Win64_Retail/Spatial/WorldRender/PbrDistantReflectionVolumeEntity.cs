using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PbrDistantReflectionVolumeEntityData")]
	public class PbrDistantReflectionVolumeEntity : PbrGenericBoxReflectionVolumeEntity
	{
		public new dynamic Data => data;

		public PbrDistantReflectionVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

