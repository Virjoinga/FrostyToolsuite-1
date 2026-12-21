using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PbrBoxReflectionVolumeEntityData")]
	public class PbrBoxReflectionVolumeEntity : PbrGenericBoxReflectionVolumeEntity
	{
		public new dynamic Data => data;

		public PbrBoxReflectionVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

