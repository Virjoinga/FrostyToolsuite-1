using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PbrSphereReflectionVolumeEntityData")]
	public class PbrSphereReflectionVolumeEntity : PbrReflectionVolumeEntity
	{
		public new dynamic Data => data;

		public PbrSphereReflectionVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

