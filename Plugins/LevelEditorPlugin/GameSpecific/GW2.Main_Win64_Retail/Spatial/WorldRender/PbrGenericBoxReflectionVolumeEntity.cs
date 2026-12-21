using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PbrGenericBoxReflectionVolumeEntityData")]
	public class PbrGenericBoxReflectionVolumeEntity : PbrReflectionVolumeEntity
	{
		public new dynamic Data => data;

		public PbrGenericBoxReflectionVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

