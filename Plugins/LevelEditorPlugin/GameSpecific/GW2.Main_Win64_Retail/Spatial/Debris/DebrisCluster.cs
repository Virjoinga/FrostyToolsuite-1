using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DebrisClusterData")]
	public class DebrisCluster : GameComponentEntity
	{
		public new dynamic Data => data;

		public DebrisCluster(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

